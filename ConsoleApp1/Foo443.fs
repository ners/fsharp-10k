namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo443 =
    | Foo of Foo442
    | Bar

[<RequireQualifiedAccess>]
module Foo443 =
    let foo: Foo443 = Foo443.Foo Foo442.foo

    let tryGetFoo (foo: Foo443) : Foo442 option =
        match foo with
        | Foo443.Foo foo -> Some foo
        | Foo443.Bar -> None
