namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8349 =
    | Foo of Foo8348
    | Bar

[<RequireQualifiedAccess>]
module Foo8349 =
    let foo: Foo8349 = Foo8349.Foo Foo8348.foo

    let tryGetFoo (foo: Foo8349) : Foo8348 option =
        match foo with
        | Foo8349.Foo foo -> Some foo
        | Foo8349.Bar -> None
