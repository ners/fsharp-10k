namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo271 =
    | Foo of Foo270
    | Bar

[<RequireQualifiedAccess>]
module Foo271 =
    let foo: Foo271 = Foo271.Foo Foo270.foo

    let tryGetFoo (foo: Foo271) : Foo270 option =
        match foo with
        | Foo271.Foo foo -> Some foo
        | Foo271.Bar -> None
