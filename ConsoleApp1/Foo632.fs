namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo632 =
    | Foo of Foo631
    | Bar

[<RequireQualifiedAccess>]
module Foo632 =
    let foo: Foo632 = Foo632.Foo Foo631.foo

    let tryGetFoo (foo: Foo632) : Foo631 option =
        match foo with
        | Foo632.Foo foo -> Some foo
        | Foo632.Bar -> None
