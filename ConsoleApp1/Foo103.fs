namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo103 = Foo of Foo102 | Bar

[<RequireQualifiedAccess>]
module Foo103 =
    let foo: Foo103 = Foo103.Foo Foo102.foo
