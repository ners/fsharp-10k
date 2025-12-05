namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo354 =
    | Foo of Foo353
    | Bar

[<RequireQualifiedAccess>]
module Foo354 =
    let foo: Foo354 = Foo354.Foo Foo353.foo

    let tryGetFoo (foo: Foo354) : Foo353 option =
        match foo with
        | Foo354.Foo foo -> Some foo
        | Foo354.Bar -> None
