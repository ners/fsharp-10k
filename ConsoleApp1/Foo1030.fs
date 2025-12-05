namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1030 =
    | Foo of Foo1029
    | Bar

[<RequireQualifiedAccess>]
module Foo1030 =
    let foo: Foo1030 = Foo1030.Foo Foo1029.foo

    let tryGetFoo (foo: Foo1030) : Foo1029 option =
        match foo with
        | Foo1030.Foo foo -> Some foo
        | Foo1030.Bar -> None
