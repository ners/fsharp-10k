namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8057 =
    | Foo of Foo8056
    | Bar

[<RequireQualifiedAccess>]
module Foo8057 =
    let foo: Foo8057 = Foo8057.Foo Foo8056.foo

    let tryGetFoo (foo: Foo8057) : Foo8056 option =
        match foo with
        | Foo8057.Foo foo -> Some foo
        | Foo8057.Bar -> None
