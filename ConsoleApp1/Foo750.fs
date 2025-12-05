namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo750 =
    | Foo of Foo749
    | Bar

[<RequireQualifiedAccess>]
module Foo750 =
    let foo: Foo750 = Foo750.Foo Foo749.foo

    let tryGetFoo (foo: Foo750) : Foo749 option =
        match foo with
        | Foo750.Foo foo -> Some foo
        | Foo750.Bar -> None
