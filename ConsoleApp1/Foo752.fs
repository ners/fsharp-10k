namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo752 =
    | Foo of Foo751
    | Bar

[<RequireQualifiedAccess>]
module Foo752 =
    let foo: Foo752 = Foo752.Foo Foo751.foo

    let tryGetFoo (foo: Foo752) : Foo751 option =
        match foo with
        | Foo752.Foo foo -> Some foo
        | Foo752.Bar -> None
