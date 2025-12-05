namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo270 =
    | Foo of Foo269
    | Bar

[<RequireQualifiedAccess>]
module Foo270 =
    let foo: Foo270 = Foo270.Foo Foo269.foo

    let tryGetFoo (foo: Foo270) : Foo269 option =
        match foo with
        | Foo270.Foo foo -> Some foo
        | Foo270.Bar -> None
