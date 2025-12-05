namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1900 =
    | Foo of Foo1899
    | Bar

[<RequireQualifiedAccess>]
module Foo1900 =
    let foo: Foo1900 = Foo1900.Foo Foo1899.foo

    let tryGetFoo (foo: Foo1900) : Foo1899 option =
        match foo with
        | Foo1900.Foo foo -> Some foo
        | Foo1900.Bar -> None
