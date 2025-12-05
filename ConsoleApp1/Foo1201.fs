namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1201 =
    | Foo of Foo1200
    | Bar

[<RequireQualifiedAccess>]
module Foo1201 =
    let foo: Foo1201 = Foo1201.Foo Foo1200.foo

    let tryGetFoo (foo: Foo1201) : Foo1200 option =
        match foo with
        | Foo1201.Foo foo -> Some foo
        | Foo1201.Bar -> None
