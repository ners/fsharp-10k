namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3907 =
    | Foo of Foo3906
    | Bar

[<RequireQualifiedAccess>]
module Foo3907 =
    let foo: Foo3907 = Foo3907.Foo Foo3906.foo

    let tryGetFoo (foo: Foo3907) : Foo3906 option =
        match foo with
        | Foo3907.Foo foo -> Some foo
        | Foo3907.Bar -> None
