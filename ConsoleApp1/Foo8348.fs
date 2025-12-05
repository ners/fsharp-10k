namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8348 =
    | Foo of Foo8347
    | Bar

[<RequireQualifiedAccess>]
module Foo8348 =
    let foo: Foo8348 = Foo8348.Foo Foo8347.foo

    let tryGetFoo (foo: Foo8348) : Foo8347 option =
        match foo with
        | Foo8348.Foo foo -> Some foo
        | Foo8348.Bar -> None
