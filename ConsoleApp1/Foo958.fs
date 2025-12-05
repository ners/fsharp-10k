namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo958 =
    | Foo of Foo957
    | Bar

[<RequireQualifiedAccess>]
module Foo958 =
    let foo: Foo958 = Foo958.Foo Foo957.foo

    let tryGetFoo (foo: Foo958) : Foo957 option =
        match foo with
        | Foo958.Foo foo -> Some foo
        | Foo958.Bar -> None
