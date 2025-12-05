namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8824 =
    | Foo of Foo8823
    | Bar

[<RequireQualifiedAccess>]
module Foo8824 =
    let foo: Foo8824 = Foo8824.Foo Foo8823.foo

    let tryGetFoo (foo: Foo8824) : Foo8823 option =
        match foo with
        | Foo8824.Foo foo -> Some foo
        | Foo8824.Bar -> None
