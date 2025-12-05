namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo977 =
    | Foo of Foo976
    | Bar

[<RequireQualifiedAccess>]
module Foo977 =
    let foo: Foo977 = Foo977.Foo Foo976.foo

    let tryGetFoo (foo: Foo977) : Foo976 option =
        match foo with
        | Foo977.Foo foo -> Some foo
        | Foo977.Bar -> None
