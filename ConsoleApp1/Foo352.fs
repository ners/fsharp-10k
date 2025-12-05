namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo352 =
    | Foo of Foo351
    | Bar

[<RequireQualifiedAccess>]
module Foo352 =
    let foo: Foo352 = Foo352.Foo Foo351.foo

    let tryGetFoo (foo: Foo352) : Foo351 option =
        match foo with
        | Foo352.Foo foo -> Some foo
        | Foo352.Bar -> None
