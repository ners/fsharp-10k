namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1024 =
    | Foo of Foo1023
    | Bar

[<RequireQualifiedAccess>]
module Foo1024 =
    let foo: Foo1024 = Foo1024.Foo Foo1023.foo

    let tryGetFoo (foo: Foo1024) : Foo1023 option =
        match foo with
        | Foo1024.Foo foo -> Some foo
        | Foo1024.Bar -> None
