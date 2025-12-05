namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8806 =
    | Foo of Foo8805
    | Bar

[<RequireQualifiedAccess>]
module Foo8806 =
    let foo: Foo8806 = Foo8806.Foo Foo8805.foo

    let tryGetFoo (foo: Foo8806) : Foo8805 option =
        match foo with
        | Foo8806.Foo foo -> Some foo
        | Foo8806.Bar -> None
