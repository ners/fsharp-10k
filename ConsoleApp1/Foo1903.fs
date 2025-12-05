namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1903 =
    | Foo of Foo1902
    | Bar

[<RequireQualifiedAccess>]
module Foo1903 =
    let foo: Foo1903 = Foo1903.Foo Foo1902.foo

    let tryGetFoo (foo: Foo1903) : Foo1902 option =
        match foo with
        | Foo1903.Foo foo -> Some foo
        | Foo1903.Bar -> None
