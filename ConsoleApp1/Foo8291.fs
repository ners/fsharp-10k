namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8291 =
    | Foo of Foo8290
    | Bar

[<RequireQualifiedAccess>]
module Foo8291 =
    let foo: Foo8291 = Foo8291.Foo Foo8290.foo

    let tryGetFoo (foo: Foo8291) : Foo8290 option =
        match foo with
        | Foo8291.Foo foo -> Some foo
        | Foo8291.Bar -> None
