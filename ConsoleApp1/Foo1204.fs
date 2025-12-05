namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1204 =
    | Foo of Foo1203
    | Bar

[<RequireQualifiedAccess>]
module Foo1204 =
    let foo: Foo1204 = Foo1204.Foo Foo1203.foo

    let tryGetFoo (foo: Foo1204) : Foo1203 option =
        match foo with
        | Foo1204.Foo foo -> Some foo
        | Foo1204.Bar -> None
