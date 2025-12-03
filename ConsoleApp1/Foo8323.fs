namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8323 = Foo of Foo8322 | Bar

[<RequireQualifiedAccess>]
module Foo8323 =
    let foo: Foo8323 = Foo8323.Foo Foo8322.foo
