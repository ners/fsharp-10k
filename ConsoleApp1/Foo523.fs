namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo523 =
    | Foo of Foo522
    | Bar

[<RequireQualifiedAccess>]
module Foo523 =
    let foo: Foo523 = Foo523.Foo Foo522.foo

    let tryGetFoo (foo: Foo523) : Foo522 option =
        match foo with
        | Foo523.Foo foo -> Some foo
        | Foo523.Bar -> None
