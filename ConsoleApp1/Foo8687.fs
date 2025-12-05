namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8687 =
    | Foo of Foo8686
    | Bar

[<RequireQualifiedAccess>]
module Foo8687 =
    let foo: Foo8687 = Foo8687.Foo Foo8686.foo

    let tryGetFoo (foo: Foo8687) : Foo8686 option =
        match foo with
        | Foo8687.Foo foo -> Some foo
        | Foo8687.Bar -> None
