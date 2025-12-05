namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo351 =
    | Foo of Foo350
    | Bar

[<RequireQualifiedAccess>]
module Foo351 =
    let foo: Foo351 = Foo351.Foo Foo350.foo

    let tryGetFoo (foo: Foo351) : Foo350 option =
        match foo with
        | Foo351.Foo foo -> Some foo
        | Foo351.Bar -> None
