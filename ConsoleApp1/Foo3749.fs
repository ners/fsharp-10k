namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3749 =
    | Foo of Foo3748
    | Bar

[<RequireQualifiedAccess>]
module Foo3749 =
    let foo: Foo3749 = Foo3749.Foo Foo3748.foo

    let tryGetFoo (foo: Foo3749) : Foo3748 option =
        match foo with
        | Foo3749.Foo foo -> Some foo
        | Foo3749.Bar -> None
