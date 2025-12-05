namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1058 =
    | Foo of Foo1057
    | Bar

[<RequireQualifiedAccess>]
module Foo1058 =
    let foo: Foo1058 = Foo1058.Foo Foo1057.foo

    let tryGetFoo (foo: Foo1058) : Foo1057 option =
        match foo with
        | Foo1058.Foo foo -> Some foo
        | Foo1058.Bar -> None
