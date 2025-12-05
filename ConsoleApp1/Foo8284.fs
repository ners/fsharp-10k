namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8284 =
    | Foo of Foo8283
    | Bar

[<RequireQualifiedAccess>]
module Foo8284 =
    let foo: Foo8284 = Foo8284.Foo Foo8283.foo

    let tryGetFoo (foo: Foo8284) : Foo8283 option =
        match foo with
        | Foo8284.Foo foo -> Some foo
        | Foo8284.Bar -> None
