namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo749 =
    | Foo of Foo748
    | Bar

[<RequireQualifiedAccess>]
module Foo749 =
    let foo: Foo749 = Foo749.Foo Foo748.foo

    let tryGetFoo (foo: Foo749) : Foo748 option =
        match foo with
        | Foo749.Foo foo -> Some foo
        | Foo749.Bar -> None
