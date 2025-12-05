namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo786 =
    | Foo of Foo785
    | Bar

[<RequireQualifiedAccess>]
module Foo786 =
    let foo: Foo786 = Foo786.Foo Foo785.foo

    let tryGetFoo (foo: Foo786) : Foo785 option =
        match foo with
        | Foo786.Foo foo -> Some foo
        | Foo786.Bar -> None
