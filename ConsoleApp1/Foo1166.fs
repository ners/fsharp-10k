namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1166 =
    | Foo of Foo1165
    | Bar

[<RequireQualifiedAccess>]
module Foo1166 =
    let foo: Foo1166 = Foo1166.Foo Foo1165.foo

    let tryGetFoo (foo: Foo1166) : Foo1165 option =
        match foo with
        | Foo1166.Foo foo -> Some foo
        | Foo1166.Bar -> None
