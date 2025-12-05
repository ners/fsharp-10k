namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo436 =
    | Foo of Foo435
    | Bar

[<RequireQualifiedAccess>]
module Foo436 =
    let foo: Foo436 = Foo436.Foo Foo435.foo

    let tryGetFoo (foo: Foo436) : Foo435 option =
        match foo with
        | Foo436.Foo foo -> Some foo
        | Foo436.Bar -> None
