namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5932 =
    | Foo of Foo5931
    | Bar

[<RequireQualifiedAccess>]
module Foo5932 =
    let foo: Foo5932 = Foo5932.Foo Foo5931.foo

    let tryGetFoo (foo: Foo5932) : Foo5931 option =
        match foo with
        | Foo5932.Foo foo -> Some foo
        | Foo5932.Bar -> None
