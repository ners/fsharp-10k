namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8424 =
    | Foo of Foo8423
    | Bar

[<RequireQualifiedAccess>]
module Foo8424 =
    let foo: Foo8424 = Foo8424.Foo Foo8423.foo

    let tryGetFoo (foo: Foo8424) : Foo8423 option =
        match foo with
        | Foo8424.Foo foo -> Some foo
        | Foo8424.Bar -> None
