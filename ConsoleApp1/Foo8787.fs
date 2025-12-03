namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8787 = Foo of Foo8786 | Bar

[<RequireQualifiedAccess>]
module Foo8787 =
    let foo: Foo8787 = Foo8787.Foo Foo8786.foo
