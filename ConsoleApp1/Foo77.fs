namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo77 =
    | Foo of Foo76
    | Bar

[<RequireQualifiedAccess>]
module Foo77 =
    let foo: Foo77 = Foo77.Foo Foo76.foo

    let tryGetFoo (foo: Foo77) : Foo76 option =
        match foo with
        | Foo77.Foo foo -> Some foo
        | Foo77.Bar -> None
