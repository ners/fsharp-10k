namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8373 =
    | Foo of Foo8372
    | Bar

[<RequireQualifiedAccess>]
module Foo8373 =
    let foo: Foo8373 = Foo8373.Foo Foo8372.foo

    let tryGetFoo (foo: Foo8373) : Foo8372 option =
        match foo with
        | Foo8373.Foo foo -> Some foo
        | Foo8373.Bar -> None
