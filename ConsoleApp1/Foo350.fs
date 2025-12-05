namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo350 =
    | Foo of Foo349
    | Bar

[<RequireQualifiedAccess>]
module Foo350 =
    let foo: Foo350 = Foo350.Foo Foo349.foo

    let tryGetFoo (foo: Foo350) : Foo349 option =
        match foo with
        | Foo350.Foo foo -> Some foo
        | Foo350.Bar -> None
