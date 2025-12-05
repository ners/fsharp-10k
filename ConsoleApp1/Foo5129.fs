namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5129 =
    | Foo of Foo5128
    | Bar

[<RequireQualifiedAccess>]
module Foo5129 =
    let foo: Foo5129 = Foo5129.Foo Foo5128.foo

    let tryGetFoo (foo: Foo5129) : Foo5128 option =
        match foo with
        | Foo5129.Foo foo -> Some foo
        | Foo5129.Bar -> None
