namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8448 =
    | Foo of Foo8447
    | Bar

[<RequireQualifiedAccess>]
module Foo8448 =
    let foo: Foo8448 = Foo8448.Foo Foo8447.foo

    let tryGetFoo (foo: Foo8448) : Foo8447 option =
        match foo with
        | Foo8448.Foo foo -> Some foo
        | Foo8448.Bar -> None
