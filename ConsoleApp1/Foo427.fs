namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo427 =
    | Foo of Foo426
    | Bar

[<RequireQualifiedAccess>]
module Foo427 =
    let foo: Foo427 = Foo427.Foo Foo426.foo

    let tryGetFoo (foo: Foo427) : Foo426 option =
        match foo with
        | Foo427.Foo foo -> Some foo
        | Foo427.Bar -> None
