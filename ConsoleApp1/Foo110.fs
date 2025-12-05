namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo110 =
    | Foo of Foo109
    | Bar

[<RequireQualifiedAccess>]
module Foo110 =
    let foo: Foo110 = Foo110.Foo Foo109.foo

    let tryGetFoo (foo: Foo110) : Foo109 option =
        match foo with
        | Foo110.Foo foo -> Some foo
        | Foo110.Bar -> None
