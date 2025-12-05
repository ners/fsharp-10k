namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2095 =
    | Foo of Foo2094
    | Bar

[<RequireQualifiedAccess>]
module Foo2095 =
    let foo: Foo2095 = Foo2095.Foo Foo2094.foo

    let tryGetFoo (foo: Foo2095) : Foo2094 option =
        match foo with
        | Foo2095.Foo foo -> Some foo
        | Foo2095.Bar -> None
