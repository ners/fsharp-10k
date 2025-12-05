namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo349 =
    | Foo of Foo348
    | Bar

[<RequireQualifiedAccess>]
module Foo349 =
    let foo: Foo349 = Foo349.Foo Foo348.foo

    let tryGetFoo (foo: Foo349) : Foo348 option =
        match foo with
        | Foo349.Foo foo -> Some foo
        | Foo349.Bar -> None
