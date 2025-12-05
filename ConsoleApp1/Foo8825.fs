namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8825 =
    | Foo of Foo8824
    | Bar

[<RequireQualifiedAccess>]
module Foo8825 =
    let foo: Foo8825 = Foo8825.Foo Foo8824.foo

    let tryGetFoo (foo: Foo8825) : Foo8824 option =
        match foo with
        | Foo8825.Foo foo -> Some foo
        | Foo8825.Bar -> None
