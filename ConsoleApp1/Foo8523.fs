namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8523 =
    | Foo of Foo8522
    | Bar

[<RequireQualifiedAccess>]
module Foo8523 =
    let foo: Foo8523 = Foo8523.Foo Foo8522.foo

    let tryGetFoo (foo: Foo8523) : Foo8522 option =
        match foo with
        | Foo8523.Foo foo -> Some foo
        | Foo8523.Bar -> None
