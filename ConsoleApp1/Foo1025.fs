namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1025 =
    | Foo of Foo1024
    | Bar

[<RequireQualifiedAccess>]
module Foo1025 =
    let foo: Foo1025 = Foo1025.Foo Foo1024.foo

    let tryGetFoo (foo: Foo1025) : Foo1024 option =
        match foo with
        | Foo1025.Foo foo -> Some foo
        | Foo1025.Bar -> None
