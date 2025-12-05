namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5053 =
    | Foo of Foo5052
    | Bar

[<RequireQualifiedAccess>]
module Foo5053 =
    let foo: Foo5053 = Foo5053.Foo Foo5052.foo

    let tryGetFoo (foo: Foo5053) : Foo5052 option =
        match foo with
        | Foo5053.Foo foo -> Some foo
        | Foo5053.Bar -> None
