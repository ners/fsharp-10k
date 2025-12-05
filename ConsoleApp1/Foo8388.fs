namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8388 =
    | Foo of Foo8387
    | Bar

[<RequireQualifiedAccess>]
module Foo8388 =
    let foo: Foo8388 = Foo8388.Foo Foo8387.foo

    let tryGetFoo (foo: Foo8388) : Foo8387 option =
        match foo with
        | Foo8388.Foo foo -> Some foo
        | Foo8388.Bar -> None
