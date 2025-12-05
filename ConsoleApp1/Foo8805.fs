namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8805 =
    | Foo of Foo8804
    | Bar

[<RequireQualifiedAccess>]
module Foo8805 =
    let foo: Foo8805 = Foo8805.Foo Foo8804.foo

    let tryGetFoo (foo: Foo8805) : Foo8804 option =
        match foo with
        | Foo8805.Foo foo -> Some foo
        | Foo8805.Bar -> None
