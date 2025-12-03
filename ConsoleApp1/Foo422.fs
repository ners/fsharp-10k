namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo422 = Foo of Foo421 | Bar

[<RequireQualifiedAccess>]
module Foo422 =
    let foo: Foo422 = Foo422.Foo Foo421.foo
