namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo899 =
    | Foo of Foo898
    | Bar

[<RequireQualifiedAccess>]
module Foo899 =
    let foo: Foo899 = Foo899.Foo Foo898.foo

    let tryGetFoo (foo: Foo899) : Foo898 option =
        match foo with
        | Foo899.Foo foo -> Some foo
        | Foo899.Bar -> None
