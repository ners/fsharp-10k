namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo733 =
    | Foo of Foo732
    | Bar

[<RequireQualifiedAccess>]
module Foo733 =
    let foo: Foo733 = Foo733.Foo Foo732.foo

    let tryGetFoo (foo: Foo733) : Foo732 option =
        match foo with
        | Foo733.Foo foo -> Some foo
        | Foo733.Bar -> None
