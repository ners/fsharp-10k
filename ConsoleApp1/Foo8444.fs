namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8444 = Foo of Foo8443 | Bar

[<RequireQualifiedAccess>]
module Foo8444 =
    let foo: Foo8444 = Foo8444.Foo Foo8443.foo
