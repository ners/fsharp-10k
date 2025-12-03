namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8492 = Foo of Foo8491 | Bar

[<RequireQualifiedAccess>]
module Foo8492 =
    let foo: Foo8492 = Foo8492.Foo Foo8491.foo
