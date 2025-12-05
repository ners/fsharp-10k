namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8786 =
    | Foo of Foo8785
    | Bar

[<RequireQualifiedAccess>]
module Foo8786 =
    let foo: Foo8786 = Foo8786.Foo Foo8785.foo

    let tryGetFoo (foo: Foo8786) : Foo8785 option =
        match foo with
        | Foo8786.Foo foo -> Some foo
        | Foo8786.Bar -> None
