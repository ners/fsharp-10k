namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8324 =
    | Foo of Foo8323
    | Bar

[<RequireQualifiedAccess>]
module Foo8324 =
    let foo: Foo8324 = Foo8324.Foo Foo8323.foo

    let tryGetFoo (foo: Foo8324) : Foo8323 option =
        match foo with
        | Foo8324.Foo foo -> Some foo
        | Foo8324.Bar -> None
