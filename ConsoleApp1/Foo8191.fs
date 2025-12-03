namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8191 = Foo of Foo8190 | Bar

[<RequireQualifiedAccess>]
module Foo8191 =
    let foo: Foo8191 = Foo8191.Foo Foo8190.foo
