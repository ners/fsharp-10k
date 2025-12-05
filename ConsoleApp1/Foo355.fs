namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo355 =
    | Foo of Foo354
    | Bar

[<RequireQualifiedAccess>]
module Foo355 =
    let foo: Foo355 = Foo355.Foo Foo354.foo

    let tryGetFoo (foo: Foo355) : Foo354 option =
        match foo with
        | Foo355.Foo foo -> Some foo
        | Foo355.Bar -> None
