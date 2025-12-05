namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2957 =
    | Foo of Foo2956
    | Bar

[<RequireQualifiedAccess>]
module Foo2957 =
    let foo: Foo2957 = Foo2957.Foo Foo2956.foo

    let tryGetFoo (foo: Foo2957) : Foo2956 option =
        match foo with
        | Foo2957.Foo foo -> Some foo
        | Foo2957.Bar -> None
